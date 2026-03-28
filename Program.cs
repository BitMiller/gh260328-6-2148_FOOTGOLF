using System.Text;

const string fileName = "..\\..\\..\\data\\fob2016.txt";

List<Versenyzo> versenyzok = new List<Versenyzo>();
//List<Versenyzo> versenyzok = new(); //> Practically equal to preceding method.
//List<Versenyzo> versenyzok = []; //> Practically equal to preceding method.

using StreamReader sr = new(fileName, Encoding.UTF8);

while (!sr.EndOfStream)
{
    Versenyzo? v = initVersenyzo(sr.ReadLine()!);
    if (v == null) throw new Exception("Versenyzo could not be constructed!");
    versenyzok.Add(v);
}

foreach (var v in versenyzok) Console.WriteLine(v);


Versenyzo? initVersenyzo(string s)
{
    bool ok = true; //> Just giving an opportunity for input checking. Currently not used/value not altered.
    string[] data = s.Split(';');

    int[] p = new int[8];
    for (int i = 0; i < 8; i++) p[i] = int.Parse(data[3+i]);

    if (ok) return new Versenyzo()
    {
        Nev = data[0],
        Kategoria = data[1],
        Egyesulet = data[2],
        Pontok = p,
    };
    else return null;
}
