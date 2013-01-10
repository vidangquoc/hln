using System;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.Text;

/// <summary>
/// Summary description for Class1
/// </summary>

namespace EWords.Classes
{    
    public class Word: DatabaseConnect
    {
        public int Id = 0;
        public String EnglishWord = "";
        public String EnglishMeaning = "";
        public String MotherLangMeaning = "";
        public String Example = "";
        public String Note = "";
        public byte[] Sound1 = new byte[0];
        public byte[] Sound2 = new byte[0];
        //public byte[] ExampleSound;
        //public byte[] MotherLangSound;
        public int Attempts=0;
        

        public Word()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public void Save()
        {
            string sql;
            if (this.Id == 0)
            {
                sql = "INSERT INTO words"; 
                sql += "(EnglishWord,EnglishMeaning,MotherLangMeaning,Example,Note,Sound1,Sound2) VALUES(";
                sql += "@EnglishWord,@EnglishMeaning,@MotherLangMeaning,@Example,@Note,@Sound1,@Sound2)";                
                this.Connect();
                this.Command.CommandText = sql;
                this.Command.Parameters.AddWithValue("@EnglishWord", this.EnglishWord);
                this.Command.Parameters.AddWithValue("@EnglishMeaning", this.EnglishMeaning);
                this.Command.Parameters.AddWithValue("@MotherLangMeaning", this.MotherLangMeaning);
                this.Command.Parameters.AddWithValue("@Example", this.Example);
                this.Command.Parameters.AddWithValue("@Note", this.Note);
                this.Command.Parameters.AddWithValue("@Sound1", this.Sound1);
                this.Command.Parameters.AddWithValue("@Sound2", this.Sound2);
                //this.Command.Parameters.AddWithValue("@GotWordSound", this.Gotw);
                this.Command.ExecuteNonQuery();
                this.Connection.Close();
            }
            else 
            {
                //sql =  "UPDATE words SET ";
                //sql += "EnglishWord='" + this.EnglishWord + "',";
                //sql += "EnglishMeaning='" + this.EnglishMeaning + "',";
                //sql += "MotherLangMeaning='" + this.MotherLangMeaning + "',";
                //sql += "Example='" + this.Example + "',";
                //sql += "EnglishSoundFile='" + this.EnglishSoundFile + "',";
                //sql += "MotherLangSoundFile='" + this.MotherLangSoundFile + "',";
                //sql += "ExtraInfo='" + this.ExtraInfo + "' ";
                //sql += "WHERE Id=" + this.Id;
                //this.ExecuteQuery(sql); 
            }
            
        }
        public void Load(int Id)
        {
            
        }
        public void PopulateData(DataRow row)
        {
            this.EnglishWord = (string)row["EnglishWord"];
            this.EnglishMeaning = (string)row["EnglishMeaning"];
            this.MotherLangMeaning = (string)row["MotherLangMeaning"];
            this.Example = (string)row["Example"];
            this.Note = (string)row["Note"];
            //Encoding encoding = new ASCIIEncoding();
            this.Sound1 = (byte[])row["Sound1"];
            this.Sound2 = (byte[])row["Sound2"];
        }
    }
}