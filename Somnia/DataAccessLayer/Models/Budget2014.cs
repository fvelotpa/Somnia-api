using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Budget2014")]
public partial class Budget2014
{
    [Column("Codice Articolo")]
    [StringLength(255)]
    public string? Codice_Articolo { get; set; }

    [Column("Descrizione articolo")]
    [StringLength(255)]
    public string? Descrizione_articolo { get; set; }

    [Column("q#")]
    public double? q_ { get; set; }

    [Column("prezzo   ")]
    public double? prezzo___ { get; set; }

    public double? fatturato { get; set; }

    public double? MP { get; set; }

    [Column("Lav int")]
    public double? Lav_int { get; set; }

    public double? LavEst { get; set; }

    [Column("Cd# Sing#")]
    public double? Cd__Sing_ { get; set; }

    [Column("Cd tot")]
    public double? Cd_tot { get; set; }

    [Column("Prezzo Unit2013")]
    public double? Prezzo_Unit2013 { get; set; }

    public double? margine { get; set; }

    [Column("%")]
    public double? _ { get; set; }

    [StringLength(255)]
    public string? F14 { get; set; }

    [Column("Codice Articolo1")]
    [StringLength(255)]
    public string? Codice_Articolo1 { get; set; }
}
