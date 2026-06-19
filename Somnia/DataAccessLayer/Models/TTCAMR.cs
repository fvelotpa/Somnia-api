using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ti_percman", "codditt")]
[Table("TTCAMR")]
public partial class TTCAMR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// perc. manut. e rip (es. 5%)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ti_percman { get; set; }

    /// <summary>
    /// totale spese sostenute nell&apos;esercizio (somma di pn_importo prinot)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_totspese { get; set; }

    /// <summary>
    /// totale costo beni ammortizz. al l&apos;inizio dell&apos;esercizio (compresi quelli con canone) ma al vaole fisc. riconosc (costo storico dedub.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_totcosineser { get; set; }

    /// <summary>
    /// totale costo beni soggetti a canone all&apos;iniio dell&apos;esercizio
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_totcoscanm { get; set; }

    /// <summary>
    /// totale valore delle vendite ponderato per giorni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_totvalvend { get; set; }

    /// <summary>
    /// totale valore acquisti ponderato per giorni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_totvalacq { get; set; }

    /// <summary>
    /// base commisurazione calcolata con ragguaglio a giorni per cessioni e acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_basecomm { get; set; }

    /// <summary>
    /// ammontare deducibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_ammondeduc { get; set; }

    /// <summary>
    /// quota da ammortizzare nei 5 anni succ.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_quotadaamm { get; set; }
}
