class Versenyzo
{
    //> Albert Laszlo;Felnott ferfi;HOLE HUNTERS;0;0;10;10;0;0;0;10
    public string Nev { get; set; }
    public string Kategoria { get; set; }
    public string Egyesulet { get; set; }
    public int[] Pontok { get; set; }
    /*
    public Versenyzo () {

    }
    */

    public override string ToString() =>
        $"Név: {Nev}\n" +
        $"\tKategória: {Kategoria}\n" +
        $"\tEgyesület: {Egyesulet}\n" +
        $"\tPontok: {string.Join(", ", Pontok)}";
}