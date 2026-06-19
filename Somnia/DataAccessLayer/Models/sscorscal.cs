using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sessione del Corso (SS)
/// </summary>
[PrimaryKey("codditt", "coc_codssco", "coc_datini")]
[Table("sscorscal")]
public partial class sscorscal
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Corso
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string coc_codssco { get; set; } = null!;

    /// <summary>
    /// data inizio corso
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime coc_datini { get; set; }

    /// <summary>
    /// inizio mattino/pomeriggio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coc_periodoini { get; set; } = null!;

    /// <summary>
    /// stato (Programmato,Fruito/Avvenuto,Annullato) defualt P
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coc_status { get; set; } = null!;

    /// <summary>
    /// datascadenza iscrizione al corso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime coc_datscad { get; set; }

    /// <summary>
    /// sede del corso
    /// </summary>
    [StringLength(150)]
    [Unicode(false)]
    public string? coc_sede { get; set; }

    /// <summary>
    /// durata descrittiva della sessione del corso (default= tabssco.tb_duratadescr)
    /// </summary>
    [StringLength(150)]
    [Unicode(false)]
    public string? coc_duratadescr { get; set; }

    /// <summary>
    /// prezzo descrittivo della sessione del corso (default= tabssco.tb_prezzodescr)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? coc_prezzodescr { get; set; }

    /// <summary>
    /// durata in ore del corso (default= tabssco.tb_durata)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal coc_durata { get; set; }

    /// <summary>
    /// prezzo del corso (default= tabssco.tb_prezzo)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal coc_prezzo { get; set; }

    /// <summary>
    /// massimo num di partecipanti al corso (0 = non definito)
    /// </summary>
    public short coc_maxpartec { get; set; }
}
