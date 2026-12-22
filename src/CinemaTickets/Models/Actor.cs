namespace cinemaTickets.Models;

public class Actor : Person
{
    public List<Actor_Movie> Actors_Movies { get; set; } = [];
}
