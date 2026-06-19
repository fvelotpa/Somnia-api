using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Spese di trasporto (per addebito al cl.)
/// </summary>
[PrimaryKey("codditt", "st_codvett", "st_codport")]
[Table("spetrasp")]
public partial class spetrasp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. vettore
    /// </summary>
    [Key]
    public short st_codvett { get; set; }

    /// <summary>
    /// Codice Porto
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string st_codport { get; set; } = null!;

    /// <summary>
    /// Mod. Addebito spese al cliente in base a P=peso V=valore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_addclie { get; set; } = null!;

    /// <summary>
    /// Mod. calcolo :P=percentuali, V=valori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_percval { get; set; } = null!;

    /// <summary>
    /// Minimo da addebitare al cliente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_minimo { get; set; }

    /// <summary>
    /// Fisso spese trasporto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_fisso { get; set; }

    /// <summary>
    /// limite scaglione 1 (peso o valore a seconda di addclie)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base1 { get; set; }

    /// <summary>
    /// limite scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base2 { get; set; }

    /// <summary>
    /// limite scaglione 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base3 { get; set; }

    /// <summary>
    /// limite scaglione 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base4 { get; set; }

    /// <summary>
    /// limite scaglione 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base5 { get; set; }

    /// <summary>
    /// limite scaglione 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base6 { get; set; }

    /// <summary>
    /// limite scaglione 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base7 { get; set; }

    /// <summary>
    /// limite scaglione 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_base8 { get; set; }

    /// <summary>
    /// valore scaglione 1 (percentuale o valore a seconda di percval)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val1 { get; set; }

    /// <summary>
    /// valore  scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val2 { get; set; }

    /// <summary>
    /// valore  scaglione 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val3 { get; set; }

    /// <summary>
    /// valore  scaglione 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val4 { get; set; }

    /// <summary>
    /// valore  scaglione 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val5 { get; set; }

    /// <summary>
    /// valore  scaglione 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val6 { get; set; }

    /// <summary>
    /// valore  scaglione 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val7 { get; set; }

    /// <summary>
    /// valore scaglione 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val8 { get; set; }

    /// <summary>
    /// valore scaglione 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_val9 { get; set; }

    /// <summary>
    /// Mod. calcolo contrassegno :P=percentuali, V=valori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_percvalcs { get; set; } = null!;

    /// <summary>
    /// Minimo da addebitare al cliente come contrassegno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_minimocs { get; set; }

    /// <summary>
    /// Fisso spese contrassegno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_fissocs { get; set; }

    /// <summary>
    /// limite scaglione 1 (peso o valore a seconda di addclie)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs1 { get; set; }

    /// <summary>
    /// limite scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs2 { get; set; }

    /// <summary>
    /// limite scaglione 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs3 { get; set; }

    /// <summary>
    /// limite scaglione 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs4 { get; set; }

    /// <summary>
    /// limite scaglione 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs5 { get; set; }

    /// <summary>
    /// limite scaglione 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs6 { get; set; }

    /// <summary>
    /// limite scaglione 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs7 { get; set; }

    /// <summary>
    /// limite scaglione 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_basecs8 { get; set; }

    /// <summary>
    /// valore scaglione 1 (percentuale o valore a seconda di percval)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs1 { get; set; }

    /// <summary>
    /// valore  scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs2 { get; set; }

    /// <summary>
    /// valore  scaglione 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs3 { get; set; }

    /// <summary>
    /// valore  scaglione 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs4 { get; set; }

    /// <summary>
    /// valore  scaglione 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs5 { get; set; }

    /// <summary>
    /// valore  scaglione 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs6 { get; set; }

    /// <summary>
    /// valore  scaglione 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs7 { get; set; }

    /// <summary>
    /// valore scaglione 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs8 { get; set; }

    /// <summary>
    /// valore scaglione 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_valcs9 { get; set; }
}
