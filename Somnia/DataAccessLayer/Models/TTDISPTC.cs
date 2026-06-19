using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("apt_progr", "instid")]
[Table("TTDISPTC")]
[Index("apt_codart", Name = "TTDISPTC_i8877")]
public partial class TTDISPTC
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progress. automatico
    /// </summary>
    [Key]
    public int apt_progr { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string apt_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino
    /// </summary>
    public short apt_magaz { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    public int apt_commeca { get; set; }

    /// <summary>
    /// lotto
    /// </summary>
    public int apt_lotto { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short apt_fase { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string apt_ubicaz { get; set; } = null!;

    /// <summary>
    /// cod. art. root (modello)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string apt_codroot { get; set; } = null!;

    /// <summary>
    /// cod. var 1 (colore)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string apt_codvar1 { get; set; } = null!;

    /// <summary>
    /// cod. var 1 (colore)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string apt_codvar2 { get; set; } = null!;

    /// <summary>
    /// cod. var 1 (colore)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string apt_codvar3 { get; set; } = null!;

    /// <summary>
    /// tipo quantita&apos; : 1 = esist. 2=ordinato 3 = impegn 4=dispon 5= prenot 6=disp. netta 10=oridnatorigamovord 11=evasorigamovord  12=residuo movord 15=qtarigamovmag
    /// </summary>
    public short apt_tipoqta { get; set; }

    /// <summary>
    /// cod. scala taglie
    /// </summary>
    public short apt_codtagl { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_qta24 { get; set; }
}
