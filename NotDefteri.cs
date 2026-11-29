namespace YMH219_NotepadApp;

public class NotDefteri
{
    public List<Not> Notlar { get; private set; }

    public NotDefteri()
    {
        this.Notlar = new List<Not>();
    }

    public void Ekle(Not not)
    {
        Notlar.Add(not);
    }
}
