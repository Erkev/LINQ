using System;

public class Rental
{
    public int BookId { get; set; }
    public int ReaderId { get; set; }
    public DateTime RentDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}