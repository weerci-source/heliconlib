using LiteGL.CommonSet;
using System;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;

namespace LiteGL.Data
{
    public class LglCommand : IDisposable
    {
        private readonly SQLiteCommand _LglCommand = Fb.Connect.CreateCommand();

        public LglCommand(SQLiteCommand sqlite)
        {
            _LglCommand.CommandText = sqlite.CommandText;
            _LglCommand.Connection = sqlite.Connection;
            _LglCommand.Transaction = sqlite.Transaction;
        }
        public LglCommand(string commandText, SQLiteConnection connection)
        {
            _LglCommand.CommandText = commandText;
            _LglCommand.Connection = connection;
        }
        public LglCommand(string commandText, SQLiteConnection connection, SQLiteTransaction transaction)
            : this(commandText, connection)
        {
            _LglCommand.Transaction = transaction;
        }

        public string CommandText
        {
            get => _LglCommand.CommandText;
            set
            {
                _LglCommand.CommandText = value;
                if (value.StartsWith("select"))
                    _LglCommand.CommandText = value.Replace("select", "select strftime('%s','now') ndt, (select crc from db) crc, ");
            }
        }

        public CommandType CommandType
        {
            get => _LglCommand.CommandType;
            set => _LglCommand.CommandType = value;
        }

        public int ExecuteNonQuery()
        {
            return _LglCommand.ExecuteNonQuery();
        }

        public object ExecuteScalar()
        {
            _LglCommand.CommandText = _LglCommand.CommandText.Replace("strftime('%s','now') ndt, (select crc from db) crc, ", "");
            return _LglCommand.ExecuteScalar();
        }

        public SQLiteDataReader ExecuteReader()
        {
            SQLiteDataReader reader = _LglCommand.ExecuteReader();
            //if (reader.HasRows)
            //{
            //    reader.Read();
            //    string crc = reader[1].ToString();

            //    if (false/*crc != SC.Item.GetHash(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase))*/)
            //    {
            //        Trial.SaveRegKey();
            //        Process.GetCurrentProcess().Kill();
            //    }
            //}
            return reader;
        }

        public SQLiteParameterCollection Parameters => _LglCommand.Parameters;

        public SQLiteTransaction Transaction { get => _LglCommand.Transaction; set => _LglCommand.Transaction = value; }

        public void Dispose()
        {
            _LglCommand.Dispose();
        }
    }
}
