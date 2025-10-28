// See https://aka.ms/new-console-template for more information

using buildercasa;

House h = new HouseBuilder().ConEstatuas().ConPiscina(20,25).Build();
Console.WriteLine(h.ToString());

HouseBuilder x = new HouseBuilder();
x.ConPuertas(15);
x.ConBanos(3);
x.ConEstatuas();
x.ConPiscina(20, 25);
House c = x.Build();
Console.WriteLine(c.ToString());


House a = new House(false,true,false,20,25,4,9);
Console.WriteLine(a);

House b = new House(false, false, false, 0, 0,0,0);
b.Estatuas = true;
b.PiscinaAncho = 20;
b.PiscinaLargo = 25;
Console.WriteLine(b);