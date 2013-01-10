using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite; 

namespace EWords.Classes
{
    public class DatabaseConnect
    {
        protected SQLiteConnection Connection;
        protected SQLiteCommand Command;
        protected SQLiteDataAdapter Adapter;
        protected DataSet DataSet = new DataSet();
        protected DataTable DataTable = new DataTable();
        protected void Connect()
        {
            Connection = new SQLiteConnection("Data Source=D:/Projects/EWords/data/data.db;Version=3;New=False;Compress=True;");
            Command = Connection.CreateCommand();
            Connection.Open();
        }
        protected void ExecuteQuery(string sql)
        {
            this.Connect();                                    
            Command.CommandText = sql;
            Command.ExecuteNonQuery();
            Connection.Close();
        }
        protected void LoadData(string sql)
        {
            this.Connect();                                    
            Adapter = new SQLiteDataAdapter(sql, this.Connection);
            this.DataSet.Reset();
            this.Adapter.Fill(DataSet);
            this.DataTable = DataSet.Tables[0];             
        }        
    }
}
