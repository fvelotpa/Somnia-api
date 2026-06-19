using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori campi matricola,  per tipologia
/// </summary>
[PrimaryKey("alv_progr", "codditt")]
[Index("alv_codart", "alv_matric", "alv_ncampo", "alv_index", "alv_datini", Name = "nnlogmnts_keysec")]
public partial class nnlogmnt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo automatico
    /// </summary>
    [Key]
    public int alv_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string alv_codart { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string alv_matric { get; set; } = null!;

    /// <summary>
    /// n. campo (sempre e solo il 3)
    /// </summary>
    public short alv_ncampo { get; set; }

    /// <summary>
    /// indice ( da 1 a 60 i moduli, 61 62 e 63 i bundle 93 94 e 96)
    /// </summary>
    public short alv_index { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime alv_datini { get; set; }

    /// <summary>
    /// Valore stringa (come è variato, dopo la variazione S=aggiunto, N=tolto ,I=invariato , cioè var. solo per nuemro utenti)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? alv_valtext { get; set; }

    /// <summary>
    /// numero utenti prima
    /// </summary>
    public int alv_numutp { get; set; }

    /// <summary>
    /// numero utenti dopo la variazione
    /// </summary>
    public int alv_numutd { get; set; }

    /// <summary>
    /// nome operatore che ha eseguito l&apos;operazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string alv_opnome { get; set; } = null!;

    /// <summary>
    /// cod. operazione variazione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string alv_codtopc { get; set; } = null!;
}
