using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Inform su articolo/magazzini
/// </summary>
[PrimaryKey("am_codart", "am_fase", "am_codmaga", "codditt")]
[Table("artmaga")]
public partial class artmaga
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string am_codart { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short am_codmaga { get; set; }

    /// <summary>
    /// Ubicazione fisica in magazzino (default di picking)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? am_ubicaz { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_scomin { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_scomax { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_minord { get; set; }

    /// <summary>
    /// Politica di riordino (F=fabbisogno con lotto, G=fabb. senza lotto M=scorta min con lotto N=scorta min senza lotto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string am_polriord { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? am_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? am_opnome { get; set; }

    /// <summary>
    /// Sottolotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_sublotto { get; set; }

    /// <summary>
    /// Lotto massimo per far scattare una nuova riga di riordino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_maxlotto { get; set; }

    /// <summary>
    /// giorno di raggruppamento in mrp (da 1 a 7 per la settimana, ecc)
    /// </summary>
    public short am_ggragg { get; set; }

    /// <summary>
    /// Periodo per ragg. : giorno, settimana, decade, quandic, mese, bimestre, trimestre, quadrim(R) , semestre (U), anno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string am_perragg { get; set; } = null!;

    /// <summary>
    /// Scorta di sicurezza (per ricalcolo scotamin/ROP) (ANCORA NON USATO )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_scosic { get; set; }

    /// <summary>
    /// Fase articolo
    /// </summary>
    [Key]
    public short am_fase { get; set; }

    /// <summary>
    /// Ubicazione di stock di default
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string am_ubicst { get; set; } = null!;

    /// <summary>
    /// Ubicazione di stock di produzione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string am_ubicpr { get; set; } = null!;

    /// <summary>
    /// Ubicazione di stock di ricevimento
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string am_ubicri { get; set; } = null!;

    /// <summary>
    /// Ubicazione di stock di uscita
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string am_ubicus { get; set; } = null!;

    /// <summary>
    /// indice di rotazione (per ora non calcolato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_indrot { get; set; }

    /// <summary>
    /// scorta minima picking
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal am_scominpk { get; set; }
}
