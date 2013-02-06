using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace HLN.Classes
{
    public class Instruction
    {
        public static XDocument InstructionDom = null;
        public static string InstructionList = "instructions.xml";
        public static string InstructionListPath = "";        
        public string GroupName = "";
        public string Name = "";
        public string InstructionMessage = "";
        public int ImplementTimes = 0;
        public int MaxImplementTimes = 2;

        public Instruction()
        {
            //load Instruction data
            Instruction.InstructionListPath = Path.Combine(Path.Combine(Common.AppPath,"XML"), Instruction.InstructionList);
            if (Instruction.InstructionDom == null)
            {
                Instruction.InstructionDom = XDocument.Load(Instruction.InstructionListPath);
            }
        }

        public void Save()
        {
            
            IEnumerable<XElement> instructions = (IEnumerable<XElement>)Instruction.InstructionDom.Element("instructions").Elements("instruction");
            XElement intructionElem = instructions.Where(w => w.Element("name").Value == this.Name).ToArray().FirstOrDefault();
            if (intructionElem != null)
            {
                XmlUtil.SetValue(intructionElem, "group_name", this.GroupName);
                XmlUtil.SetValue(intructionElem, "name", this.Name);
                XmlUtil.SetValue(intructionElem, "instruction_message", this.InstructionMessage);
                XmlUtil.SetValue(intructionElem, "implement_times", this.ImplementTimes);
                XmlUtil.SetValue(intructionElem, "max_implement_times", this.MaxImplementTimes);
            }            
            Instruction.InstructionDom.Save(Instruction.InstructionListPath);

        }
        public bool Load(string name)
        {
            IEnumerable<XElement> instructions = (IEnumerable<XElement>)Instruction.InstructionDom.Element("instructions").Elements("instruction");
            XElement intructionElem = instructions.Where(w => XmlUtil.GetValue(w, "name") == name).FirstOrDefault();
            if (intructionElem != null)
            {               
                this.GroupName = XmlUtil.GetValue(intructionElem, "group_name");
                this.Name = XmlUtil.GetValue(intructionElem, "name");
                this.InstructionMessage = XmlUtil.GetValue(intructionElem, "instruction_message");
                this.ImplementTimes = XmlUtil.GetIntValue(intructionElem, "implement_times");
                this.MaxImplementTimes = XmlUtil.GetIntValue(intructionElem, "max_implement_times");                
                return true;
            }
            return false;
        }

        public void Delete()
        {
            IEnumerable<XElement> instructions = (IEnumerable<XElement>)Instruction.InstructionDom.Element("instructions").Elements("instruction");
            XElement intructionElem = instructions.Where(w => w.Element("name").Value == this.Name).ToArray().FirstOrDefault();
            if (intructionElem != null)
            {
                intructionElem.Remove();
            }
            Instruction.InstructionDom.Save(Instruction.InstructionListPath);
        }
        public static void IncreaseImplementTimes(string name)
        {
            Instruction instruct = new Instruction();
            instruct.Load(name);
            instruct.ImplementTimes++;
            if (instruct.ImplementTimes == instruct.MaxImplementTimes)
            {
                instruct.Delete();
            }
            else
            {
                instruct.Save();
            }
        }

        public static string GetInstructions(string[] instructionNames)
        {
            List<Instruction> instructionList = new List<Instruction>();
            IEnumerable<XElement> instructions = Instruction.InstructionDom.Element("instructions").Elements("instruction").Where(i => instructionNames.Contains(i.Element("name").Value) );
            foreach (XElement intructionElem in instructions)
            {
                Instruction instruction = new Instruction();
                instruction.GroupName = XmlUtil.GetValue(intructionElem, "group_name");
                instruction.Name = XmlUtil.GetValue(intructionElem, "name");
                instruction.InstructionMessage = XmlUtil.GetValue(intructionElem, "instruction_message");
                instruction.ImplementTimes = XmlUtil.GetIntValue(intructionElem, "implement_times");
                instruction.MaxImplementTimes = XmlUtil.GetIntValue(intructionElem, "max_implement_times");
                instructionList.Add(instruction);
            }
            string instruction_messages = "";
            foreach (Instruction instruct in instructionList)
            {
                if (instruct.ImplementTimes < instruct.MaxImplementTimes)
                {
                    instruction_messages += (instruction_messages != "" ? ", " : "") + instruct.InstructionMessage;
                }
            }
            return instruction_messages;
        }        

        public static void ShowInstruction(string instruction, ToolTip tooltip, IWin32Window window)
        {
            Instruction.ShowInstructions(new string[1] { instruction }, tooltip, window);
        }
        
        public static void ShowInstructions(string[] instructions, ToolTip tooltip, IWin32Window window)
        {
            string instructionContents = Instruction.GetInstructions(instructions);
            if (instructionContents != "")
            {
                Point point = new Point();
                point.X = Cursor.Position.X - ((Form)window).Left;
                point.Y = Cursor.Position.Y - ((Form)window).Top - 40;
                tooltip.Show(instructionContents, window, point);                         
            }
        }        
    }
}