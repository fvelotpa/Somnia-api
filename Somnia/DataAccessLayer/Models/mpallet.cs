using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Pallets righe (unità logistiche)
/// </summary>
[PrimaryKey("mp_idpall", "mp_riga", "codditt")]
[Table("mpallet")]
[Index("mp_idpall", Name = "mpallet_i450")]
[Index("mp_barcode", Name = "mpallet_i560")]
[Index("mp_codalflot", Name = "mpallet_mp_codalflot")]
[Index("mp_quant", Name = "mpallet_mp_quant")]
public partial class mpallet
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// ID Pallet (numerico di 12 code 39 barcode) progressivo
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string mp_idpall { get; set; } = null!;

    /// <summary>
    /// numero riga nel pallet (sempre 1 se monoprodotto / monolotto)
    /// </summary>
    [Key]
    public int mp_riga { get; set; }

    /// <summary>
    /// codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mp_codart { get; set; } = null!;

    /// <summary>
    /// Data e ora di generazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mp_datins { get; set; }

    /// <summary>
    /// fase articolo
    /// </summary>
    public short mp_fase { get; set; }

    /// <summary>
    /// quantità (espressa in un. di misura principale prodotto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_quant { get; set; }

    /// <summary>
    /// Unita&apos; di misura del barcode (relativo al campo colli)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_unmis { get; set; } = null!;

    /// <summary>
    /// quantità in colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_colli { get; set; }

    /// <summary>
    /// barcode articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mp_barcode { get; set; } = null!;

    /// <summary>
    /// numero lotto
    /// </summary>
    public int mp_lotto { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string mp_matric { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    public int mp_commeca { get; set; }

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
    /// barcode della riga (es. articolo + lotto) (per ora non usato)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mp_barcoder { get; set; }

    /// <summary>
    /// Tipo Documento da cui è generato ( o a cui è assegnato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_mxtipork { get; set; } = null!;

    /// <summary>
    /// Anno (idem)
    /// </summary>
    public short mp_mxanno { get; set; }

    /// <summary>
    /// Serie documento(idem)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_mxserie { get; set; } = null!;

    /// <summary>
    /// Numero documento(idem)
    /// </summary>
    public int mp_mxnumdoc { get; set; }

    /// <summary>
    /// Riga documento(idem)
    /// </summary>
    public int mp_mxriga { get; set; }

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
    /// cod. cliente/fornitore di acquisto
    /// </summary>
    public int mp_conto { get; set; }

    /// <summary>
    /// cod. destinaz. cliente/fornitore di acquisto ... (?)
    /// </summary>
    public int mp_coddest { get; set; }
}
