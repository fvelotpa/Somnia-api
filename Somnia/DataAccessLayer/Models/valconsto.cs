using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori campi contratto,  per tipologia
/// </summary>
[PrimaryKey("alv_numcontr", "alv_ncampo", "alv_index", "alv_datini", "codditt")]
[Table("valconsto")]
public partial class valconsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// n. contratto
    /// </summary>
    [Key]
    public int alv_numcontr { get; set; }

    /// <summary>
    /// n. campo
    /// </summary>
    [Key]
    public short alv_ncampo { get; set; }

    /// <summary>
    /// indice per campi a valori multipli (0 se multi=N)
    /// </summary>
    [Key]
    public short alv_index { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime alv_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime alv_datfin { get; set; }

    /// <summary>
    /// valore numerico attribuito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal alv_valdouble { get; set; }

    /// <summary>
    /// valore data attribuito
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alv_valdata { get; set; }

    /// <summary>
    /// Valore stringa a ttribuito (S/N se multiplo precaricato)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? alv_valtext { get; set; }

    /// <summary>
    /// Valore combobox attribuito
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string alv_valcombo { get; set; } = null!;

    /// <summary>
    /// tipo campo
    /// </summary>
    public short alv_tipcamp { get; set; }

    /// <summary>
    /// Cod. tipo articolo
    /// </summary>
    public short alv_codtipa { get; set; }

    /// <summary>
    /// descr. valore combo da comtipa
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_desval { get; set; }

    /// <summary>
    /// desc. campo da camtipa
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_descamp { get; set; }

    /// <summary>
    /// Campo multiplo (es. attore in un articolo  film) (da camtipa) (F=riga multi lato sing)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_multi { get; set; } = null!;

    /// <summary>
    /// cod. tipo variante
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? alv_codvari { get; set; }

    /// <summary>
    /// Link prodotto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_linkpr { get; set; } = null!;

    /// <summary>
    /// Link nuova ricerca (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_linkric { get; set; } = null!;

    /// <summary>
    /// gest. lingua (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_gestling { get; set; } = null!;

    /// <summary>
    /// cod. lingua (tabling di arcproc)
    /// </summary>
    public short alv_codling { get; set; }

    /// <summary>
    /// val. variante
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? alv_valvari { get; set; }

    /// <summary>
    /// descr. valore variante
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? alv_desvvar { get; set; }

    /// <summary>
    /// cod. articolo (link prodotto)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? alv_codartl { get; set; }

    /// <summary>
    /// Campo/attributo di ricerca (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_flcamporic { get; set; } = null!;

    /// <summary>
    /// il valore è un url (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_flurl { get; set; } = null!;
}
