class PodCast
{
    private List<Episodio> episodios = new List<Episodio>();
    public PodCast(string Host, string Nome)
    {
        this.Host = Host;
        this.Nome = Nome;
    }

    public string Host { get;}
    public string Nome { get; }
    public int TotalEpisodios => episodios.Count;

    public void AdicionarEpisodio(Episodio episodio)
    {
        episodios.Add(episodio);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Postcast {Nome} Apresentado por {Host}:\n");
        foreach (var episodio in episodios.OrderBy(e => e.Ordem))
        {
            Console.WriteLine($"{episodio.Resumo}");
        }
        Console.WriteLine($"\nEste podcast possui {TotalEpisodios} episodios");
    }
}

