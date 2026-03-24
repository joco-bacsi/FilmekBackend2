using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOS;

public record class FilmekDto(
    int Id, 
    [Required] string Rendezo, 
    [Required] string Cim, 
    [Required] string Mufaj, 
    TimeOnly Hossz, 
    [Required] string Nyelv, 
    DateOnly MegjelenesiDatum,
    double ImDbErtekeles, 
    double SajatErtekeles
);
