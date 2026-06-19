using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimentazioni merci e stoccaggio
/// </summary>
[PrimaryKey("mu_idmovub", "codditt")]
[Table("movubic")]
public partial class movubic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo
    /// </summary>
    [Key]
    public int mu_idmovub { get; set; }

    /// <summary>
    /// Nome operatore (è la chiave di una sessione tente; gestita una sola sessione utente alla volta )
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mu_opnome { get; set; } = null!;

    /// <summary>
    /// Data movimento (info testata epr elenco dei sospesi... non usata per generare il doc...)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mu_datmov { get; set; }

    /// <summary>
    /// id pallet (da spostare) (puo&apos; non esserci)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mu_idpall { get; set; } = null!;

    /// <summary>
    /// riga nel pallet (spostare) (sempre 1... se monolotto)
    /// </summary>
    public int mu_rigapall { get; set; }

    /// <summary>
    /// barcode dell&apos;articolo (o articolo/fase o articolo taglia)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mu_barcode { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mu_codart { get; set; } = null!;

    /// <summary>
    /// fase articolo
    /// </summary>
    public short mu_fase { get; set; }

    /// <summary>
    /// Numero matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mu_matric { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int mu_lotto { get; set; }

    /// <summary>
    /// commessa partenza
    /// </summary>
    public int mu_commecap { get; set; }

    /// <summary>
    /// commessa arrivo
    /// </summary>
    public int mu_commecaa { get; set; }

    /// <summary>
    /// Descr.  taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mu_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia (TCO)
    /// </summary>
    public short mu_tcindtagl { get; set; }

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mu_unmis { get; set; } = null!;

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mu_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) da spostare (la qta pall si assume = 1 sempre)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mu_quant { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mu_note { get; set; }

    /// <summary>
    /// magazzino partenza
    /// </summary>
    public short mu_magaz1 { get; set; }

    /// <summary>
    /// magazzino arrivo
    /// </summary>
    public short mu_magaz2 { get; set; }

    /// <summary>
    /// Ubicazione partenza
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mu_ubicazp { get; set; } = null!;

    /// <summary>
    /// Ubicazione arrivo
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mu_ubicaza { get; set; } = null!;

    /// <summary>
    /// Data e ora ultimo agg.riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mu_ultagg { get; set; }

    /// <summary>
    /// Records sospesi S/N (come un dato di testata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mu_flsosp { get; set; } = null!;

    /// <summary>
    /// Tipo di gestione E=carica e scarica C=carica solo S=scarica solo (per le rettifiche invent.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mu_flcarscar { get; set; } = null!;
}
