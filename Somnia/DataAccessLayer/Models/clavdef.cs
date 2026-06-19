using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi definitivio c/to lavoro
/// </summary>
[PrimaryKey("codditt", "cd_codart", "cd_fase", "cd_magaz", "cd_tipork", "cd_anno", "cd_serie", "cd_numdoc", "cd_riga")]
[Table("clavdef")]
public partial class clavdef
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
    public string cd_codart { get; set; } = null!;

    /// <summary>
    /// fase articolo
    /// </summary>
    [Key]
    public short cd_fase { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short cd_magaz { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cd_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short cd_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string cd_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int cd_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int cd_riga { get; set; }

    /// <summary>
    /// Causale di magazzino
    /// </summary>
    public short cd_causale { get; set; }

    /// <summary>
    /// Tipo c/to lavoro: C=passivo, P=produzione, V = c/to visione, A=C/to lavoro attivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cd_tipocl { get; set; } = null!;

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cd_datdoc { get; set; }

    /// <summary>
    /// Commessa di C.A. (presa dal doc. di origine)
    /// </summary>
    public int cd_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A. (presa dal doc. di origine)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string cd_subcommeca { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A. 2 (presa dal doc. di origine)
    /// </summary>
    public int cd_commeca2 { get; set; }

    /// <summary>
    /// Subcommessa 2 di C.A. (presa dal doc. di origine)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string cd_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// Numero di lotto (solo informativo)
    /// </summary>
    public int cd_lotto { get; set; }

    /// <summary>
    /// ubic. dinamica (solo informativo)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string cd_ubicaz { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo su riga documento (solo informativo)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cd_descr { get; set; }

    /// <summary>
    /// Descrizione articolo 2 su riga documento (solo informativo)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? cd_desint { get; set; }

    /// <summary>
    /// note articolo su riga documento (solo informativo)
    /// </summary>
    [Unicode(false)]
    public string? cd_note { get; set; }

    /// <summary>
    /// Saldo quantità alla data ultimo aggiornamento progressivi c/to lavoro di anagrafica ditta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int cd_conto { get; set; }

    /// <summary>
    /// Cod. destinazione
    /// </summary>
    public int cd_coddest { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cd_riferim { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short cd_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string cd_alfpar { get; set; } = null!;

    /// <summary>
    /// Num. partita
    /// </summary>
    public int cd_numpar { get; set; }

    /// <summary>
    /// Data partita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cd_datpar { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant24 { get; set; }

    /// <summary>
    /// valore giacenza (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_valore { get; set; }
}
