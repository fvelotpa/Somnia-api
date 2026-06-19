using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// matricole, transazione, dettglio moduli
/// </summary>
[PrimaryKey("qtd_progr", "qtd_progrd", "codditt")]
[Table("nqtransmatd")]
public partial class nqtransmatd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo delle transazioni
    /// </summary>
    [Key]
    public int qtd_progr { get; set; }

    /// <summary>
    /// progressivo delle transazioni riga dettaglio
    /// </summary>
    [Key]
    public int qtd_progrd { get; set; }

    /// <summary>
    /// cod. modulo
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qtd_codssmo { get; set; } = null!;

    /// <summary>
    /// descr modulo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string qtd_desssmo { get; set; } = null!;

    /// <summary>
    /// cod tecnico del modulo a 3 caratteri (es. 001 ) quello di actkey, busruila, ECC.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qtd_codtecnico { get; set; } = null!;

    /// <summary>
    /// cod commerciale  (es. 02 ) (come da listino)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qtd_codcomm { get; set; } = null!;

    /// <summary>
    /// è un bundle? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_bundle { get; set; } = null!;

    /// <summary>
    /// il modulo  è compreso in un bundle ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_nelbundle { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è aggiuto tra gli acquistati ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_aggaquistato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è aggiunto tra gli attivato/utilizzato ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_aggutilizzato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è stato aggiunto tra i disdettati  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_aggdisdettato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è tolto  tra gli acquistati ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_tolaquistato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è tolto tra gli attivato/utilizzato ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_tolutilizzato { get; set; } = null!;

    /// <summary>
    /// il modulo/bundle è stato tolto  tra i disdettati  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_toldisdettato { get; set; } = null!;

    /// <summary>
    /// valore  canone a listino che si aggiunge o si toglie (-) (secondo i dati del listino in vigore al momento dell&apos;acquisto) (updatata se aumento il n. utenti) della variazione in + o – di quel modulo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qtd_canonel { get; set; }

    /// <summary>
    /// valore licenza a listino (idem cs) della variazione in + o – di quel modulo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qtd_licenzal { get; set; }

    /// <summary>
    /// valore  canone effettivo che si aggiunge o si toglie (-)  (updatata se aumento il n. utenti) (se non lo so,come quello a listino) (significativo per i ns utenti finali ) della variazione in + o – di quel modulo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qtd_canoneef { get; set; }

    /// <summary>
    /// valore licenza effettivo (idem cs) della variazione in + o – di quel modulo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qtd_licenzaef { get; set; }

    /// <summary>
    /// data decorrenza canone su quel modulo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qtd_datderr { get; set; }

    /// <summary>
    /// data effetto disdetta canone su quel modulo (es 31/12/2012) cioè la data di scadenza del canone, già disdettato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qtd_dateffdisd { get; set; }

    /// <summary>
    /// Cond. comm del modulo : S=acquistato normale, N=non acquistato, C=parco conc P=pregresso D=developer E =pregr developers F=moduli fuori forfait B=busframe K=pacchetto DK/DWE/EM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qtd_condmodulo { get; set; } = null!;
}
