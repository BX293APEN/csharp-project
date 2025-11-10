using System;

namespace IOSetting{
    public class IOSet{
        public string print(string strLine){
            Console.WriteLine(strLine);
            return strLine;
        }
        public string input(string strLine = ""){
            this.print(strLine);
            string val = Console.ReadLine();
            return val;
        }
    }
}