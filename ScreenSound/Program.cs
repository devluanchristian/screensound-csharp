Episodio ep1 = new Episodio(45, 1,"Teste resumo");
ep1.AdicionarConvidados("Maria");
ep1.AdicionarConvidados("João");

Episodio ep2 = new Episodio(45, 2, "Teste resumo 2");
ep2.AdicionarConvidados("Maria");
ep2.AdicionarConvidados("João");





PodCast podCast1 = new PodCast("Luan", "PodPah");

podCast1.AdicionarEpisodio(ep1);
podCast1.AdicionarEpisodio(ep2);

podCast1.ExibirDetalhes();