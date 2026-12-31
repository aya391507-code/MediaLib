namespace MediaLib.Shared;

public record LivreDto(int Id, string Titre, string Auteur, string Categorie,
    int AnneePublication, int NombreDisponibles, string? CouvertureUrl);

public record LivreDetailDto(int Id, string Titre, string ISBN, string Resume,
    int AnneePublication, int NombreExemplaires, int NombreDisponibles,
    string? CouvertureUrl, int AuteurId, string Auteur,
    int CategorieId, string Categorie);

public record PageResultat<T>(IReadOnlyList<T> Elements, int Page,
    int TaillePage, int Total);