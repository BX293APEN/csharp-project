// See https://aka.ms/new-console-template for more information

using IOSetting; // 名前空間を指定

class Program {
    static void Main(){
        IOSet io = new IOSet();
        string name = io.input("名前を入力してください: ");
        io.print($"こんにちは、{name}さん！");
    }
}

