using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// matricole , storico, dettaglio moduli
/// </summary>
[PrimaryKey("qmd_matric", "qmd_tipochiave", "qmd_codsspr", "qmd_progr", "qmd_codssmo", "codditt")]
[Table("nqmatrstd")]
public partial class nqmatrstd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto (BUS) da tabsspr
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string qmd_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo chiave (es BX/BE/WX/WE)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string qmd_tipochiave { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string qmd_matric { get; set; } = null!;

    /// <summary>
    /// progressivo foto della matricola (di nqmatrsto)
    /// </summary>
    [Key]
    public int qmd_progr { get; set; }

    /// <summary>
    /// cod. modulo
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qmd_codssmo { get; set; } = null!;

    /// <summary>
    /// descr modulo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string qmd_desssmo { get; set; } = null!;

    /// <summary>
    /// cod tecnico del modulo a 3 caratteri (es. 001 ) quello di actkey, busruila, ECC.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qmd_codtecnico { get; set; } = null!;

    /// <summary>
    /// cod commerciale  (es. 02 ) (come da listino)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qmd_codcomm { get; set; } = null!;

    /// <summary>
    /// è un bundle? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_bundle { get; set; } = null!;

    /// <summary>
    /// il modulo  è compreso in un bundle ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_nelbundle { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è acquistato ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_aquistato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è attivato/utilizzato ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_utilizzato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è stato disdettato  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_disdettato { get; set; } = null!;

    /// <summary>
    /// valore  canone a listino (secondo i dati del listino in vigore al momento dell&apos;acquisto) (updatata se aumento il n. utenti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qmd_canonel { get; set; }

    /// <summary>
    /// valore licenza a listino (idem cs)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qmd_licenzal { get; set; }

    /// <summary>
    /// valore  canone effettivo (updatata se aumento il n. utenti) (se non lo so,come quello a listino) (significativo per i ns utenti finali )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qmd_canoneef { get; set; }

    /// <summary>
    /// valore licenza effettivo (idem cs)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qmd_licenzaef { get; set; }

    /// <summary>
    /// data decorrenza canone su quel modulo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qmd_datderr { get; set; }

    /// <summary>
    /// data effetto disdetta canone su quel modulo (es 31/12/2012) cioè la data di scadenza del canone, già disdettato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qmd_dateffdisd { get; set; }

    /// <summary>
    /// Cond. comm del modulo : S=acquistato normale, N=non acquistato, C=parco conc P=pregresso D=developer E =pregr developers F=moduli fuori forfait B=busframe K=pacchetto DK/DWE/EM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qmd_condmodulo { get; set; } = null!;
}
