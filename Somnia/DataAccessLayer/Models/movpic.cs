using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe picking list
/// </summary>
[PrimaryKey("mp_idpick", "mp_rigapick", "mp_riga", "codditt")]
[Table("movpic")]
[Index("mp_codalflot", Name = "movpic_alo_codalf")]
[Index("codditt", "mp_codart", "mp_fase", "mp_lotto", "mp_ubicaz", Name = "movpic_articoloubic")]
[Index("codditt", "mp_mxtipork", "mp_mxanno", "mp_mxserie", "mp_mxnumdoc", "mp_mxriga", Name = "movpic_movmag")]
public partial class movpic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id picking
    /// </summary>
    [Key]
    public int mp_idpick { get; set; }

    /// <summary>
    /// numero riga del pick (1 , se non groupage)
    /// </summary>
    [Key]
    public int mp_rigapick { get; set; }

    /// <summary>
    /// Riga numero progr.  della riga  del pick
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_riga { get; set; }

    /// <summary>
    /// ??? per spezza riga?? non credo serva ....
    /// </summary>
    public int mp_subriga { get; set; }

    /// <summary>
    /// id pallet (di carico)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mp_idpall { get; set; } = null!;

    /// <summary>
    /// riga nel pallet (di carico)
    /// </summary>
    public int mp_rigapall { get; set; }

    /// <summary>
    /// num. pacco/pallet in uscita
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mp_numpack { get; set; } = null!;

    /// <summary>
    /// riga nel pacco/pallet in uscita
    /// </summary>
    public int mp_rigapack { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mp_codart { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_unmis { get; set; } = null!;

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_quant { get; set; }

    /// <summary>
    /// Numero matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mp_matric { get; set; }

    /// <summary>
    /// Colli riscontrati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_colliriscr { get; set; }

    /// <summary>
    /// Quantita&apos; riscontrati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_quantriscr { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int mp_lotto { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_ump { get; set; } = null!;

    /// <summary>
    /// note (indicate dal magazziniere) editabile
    /// </summary>
    [Unicode(false)]
    public string? mp_note { get; set; }

    /// <summary>
    /// fase articolo
    /// </summary>
    public short mp_fase { get; set; }

    /// <summary>
    /// Ubicazione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mp_ubicaz { get; set; } = null!;

    /// <summary>
    /// commessa
    /// </summary>
    public int mp_commeca { get; set; }

    /// <summary>
    /// Codice a barre prodotto (ean, di solito)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mp_barcode { get; set; } = null!;

    /// <summary>
    /// Codice a barre riga pallet
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mp_barcoder { get; set; } = null!;

    /// <summary>
    /// Id. lotto alfan.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mp_codalflot { get; set; } = null!;

    /// <summary>
    /// Data scadenza lotto  (da analotti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mp_datscadlot { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mp_ultagg { get; set; }

    /// <summary>
    /// Evasione C/S (serve nei contesti in cui il magazziniere puo decidere se in conto o a saldo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_flevas { get; set; } = null!;

    /// <summary>
    /// Descr.  taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mp_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia (TCO)
    /// </summary>
    public short mp_tcindtagl { get; set; }

    /// <summary>
    /// Tipo documento (ordine forn, nota di prelievo  )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_mxtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mp_mxanno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_mxserie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int mp_mxnumdoc { get; set; }

    /// <summary>
    /// riga documento
    /// </summary>
    public int mp_mxriga { get; set; }

    /// <summary>
    /// flag riga completata in riscontro ..
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_flcompl { get; set; } = null!;

    /// <summary>
    /// Ubicazione di destinazione (in caso di causale doppia di riga sulla nota di prelievo)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mp_ubicazd { get; set; } = null!;
}
