namespace GameStore.DTOS;

public record class FilmekUpdateDto(
     
    string Rendezo, 
    string Cim, 
     string Mufaj, 
    TimeOnly Hossz, 
     string Nyelv, 
    DateOnly MegjelenesiDatum,
    double ImDbErtekeles, 
    double SajatErtekeles
);

