using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe Packing Lists
/// </summary>
[PrimaryKey("mp_anno", "mp_serie", "mp_numdoc", "mp_riga", "codditt")]
[Table("movpac")]
public partial class movpac
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mp_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mp_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mp_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_riga { get; set; }

    /// <summary>
    /// num. pacco (sscc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mp_numpack { get; set; } = null!;

    /// <summary>
    /// descr. tipo pacco
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mp_despack { get; set; }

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
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mp_descr { get; set; }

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
    /// Peso lordo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_peso { get; set; }

    /// <summary>
    /// Peso netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_pesonetto { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int mp_lotto { get; set; }

    /// <summary>
    /// Descrizione articolo (estensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mp_desint { get; set; }

    /// <summary>
    /// Cod. contenitore
    /// </summary>
    public short mp_codvuo { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_ump { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mp_note { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mp_ultagg { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mp_mmanno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_mmserie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mp_mmnumdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int mp_mmriga { get; set; }

    /// <summary>
    /// volume
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_volume { get; set; }

    /// <summary>
    /// Codice a barre (ean) (sscc, etichetta logistica)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mp_code { get; set; } = null!;

    /// <summary>
    /// Data scadenza lotto (sscc, etichetta logistica) (da analotti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mp_datscad { get; set; }

    /// <summary>
    /// taglia TCO
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mp_tctaglia { get; set; } = null!;

    /// <summary>
    /// indice taglia TCO
    /// </summary>
    public short mp_indtagl { get; set; }

    /// <summary>
    /// Codice pallet
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? mp_idpallet { get; set; }
}
