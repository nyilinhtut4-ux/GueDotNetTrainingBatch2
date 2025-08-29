using GueDotNetTrainingBatch2;

service gue = new service();
Console.WriteLine("data is loading");
Console.WriteLine();
gue.Read();
Console.WriteLine("data is creating");
Console.WriteLine();
gue.Create();
Console.WriteLine("data is updating");
Console.WriteLine();
gue.Update();
Console.WriteLine("data is deleting");
Console.WriteLine();
gue.Delete();