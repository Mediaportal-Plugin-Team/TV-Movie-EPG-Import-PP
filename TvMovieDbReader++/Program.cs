// 32-bit helper process for TV Movie EPG Import++.
// The x64 TV Server cannot load Microsoft.Jet.OLEDB.4.0, so all Clickfinder database
// queries are executed in this 32-bit process and returned over stdin/stdout.

using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Text;

namespace TvMovieDbReaderPlusPlus
{
  class Program
  {
    private const char DELIMITER = '\0';

    static int Main(string[] args)
    {
      OleDbConnection dbConn = null;
      try
      {
        string strDbPath = null;
        if (args.Length >= 1)
          strDbPath = args[0].Trim('"');

        if (String.IsNullOrEmpty(strDbPath) || !File.Exists(strDbPath))
        {
          Console.WriteLine("ERROR: Database file invalid: " + strDbPath);
          return 0;
        }

        dbConn = new OleDbConnection(
          string.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Mode=Share Deny None;Jet OLEDB:Engine Type=5;Jet OLEDB:Database Locking Mode=1;", strDbPath));
        dbConn.Open();

        Console.WriteLine("OPEN");

        while (true)
        {
          string strLine = Console.ReadLine();
          if (strLine == null)
            break;
          if (strLine.Trim().Length == 0)
            continue;

          if (strLine == "Close")
          {
            Console.WriteLine("CLOSE");
            return 0;
          }

          if (strLine.StartsWith("Query "))
          {
            string sql;
            try
            {
              sql = Encoding.UTF8.GetString(Convert.FromBase64String(strLine.Substring(6)));
            }
            catch (Exception ex)
            {
              Console.WriteLine("ERROR: Invalid query encoding: " + ex.Message);
              continue;
            }
            RunQuery(dbConn, sql);
            continue;
          }

          Console.WriteLine("ERROR: Unknown command");
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("ERROR: " + ex.Message);
      }
      finally
      {
        if (dbConn != null)
        {
          try { dbConn.Close(); }
          catch (Exception) { }
        }
      }
      return 0;
    }

    private static void RunQuery(OleDbConnection dbConn, string sql)
    {
      OleDbTransaction transaction = null;
      try
      {
        using (OleDbCommand command = new OleDbCommand(sql, dbConn))
        {
          transaction = dbConn.BeginTransaction(IsolationLevel.ReadCommitted);
          command.Transaction = transaction;

          using (OleDbDataReader reader = command.ExecuteReader(CommandBehavior.SequentialAccess))
          {
            StringBuilder sb = new StringBuilder(1024);
            int fieldCount = reader.FieldCount;

            sb.Clear();
            for (int i = 0; i < fieldCount; i++)
            {
              if (i > 0) sb.Append(DELIMITER);
              sb.Append(reader.GetName(i));
            }
            Console.WriteLine("COLS " + Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString())));

            while (reader.Read())
            {
              sb.Clear();
              for (int i = 0; i < fieldCount; i++)
              {
                if (i > 0) sb.Append(DELIMITER);
                sb.Append(FormatValue(reader.GetValue(i)));
              }
              Console.WriteLine("ROW " + Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString())));
            }

            Console.WriteLine("ROWS_END");
            reader.Close();
          }

          transaction.Commit();
        }
      }
      catch (Exception ex)
      {
        if (transaction != null)
        {
          try { transaction.Rollback(); }
          catch (Exception) { }
        }
        Console.WriteLine("ERROR: " + ex.Message);
      }
    }

    private static string FormatValue(object value)
    {
      if (value == null || value is DBNull)
        return String.Empty;
      if (value is DateTime)
        return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
      if (value is bool)
        return ((bool)value) ? "True" : "False";
      IFormattable formattable = value as IFormattable;
      if (formattable != null)
        return formattable.ToString(null, CultureInfo.InvariantCulture);
      return value.ToString();
    }
  }
}
