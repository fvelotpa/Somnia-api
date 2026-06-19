using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ti_progr", "codditt")]
[Table("TTINCSOSP")]
public partial class TTINCSOSP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int ti_progr { get; set; }

    /// <summary>
    /// data reg incasso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ti_datreg { get; set; }

    /// <summary>
    /// num reg. incasso
    /// </summary>
    public int ti_numreg { get; set; }

    /// <summary>
    /// riga reg. incasso
    /// </summary>
    public int ti_riga { get; set; }

    /// <summary>
    /// data reg. originaria (fattura)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ti_datregor { get; set; }

    /// <summary>
    /// num. reg origin. (fattura)
    /// </summary>
    public int ti_numregor { get; set; }

    /// <summary>
    /// num riga reg. orig.
    /// </summary>
    public int ti_rigaor { get; set; }

    /// <summary>
    /// num doc. originario
    /// </summary>
    public int ti_numdoc { get; set; }

    /// <summary>
    /// alfa doc originario
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ti_alfdoc { get; set; } = null!;

    /// <summary>
    /// data doc. originaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ti_datdoc { get; set; }

    /// <summary>
    /// num. protocollo orig.
    /// </summary>
    public int ti_numprot { get; set; }

    /// <summary>
    /// cod. cliente/forn
    /// </summary>
    public int ti_conto { get; set; }

    /// <summary>
    /// cod. iva orig.
    /// </summary>
    public short ti_codiva { get; set; }

    /// <summary>
    /// causale reg. orig.
    /// </summary>
    public short ti_causale { get; set; }

    /// <summary>
    /// imponib (quota dell&apos;orig)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_imponib { get; set; }

    /// <summary>
    /// imposta (quota dell&apos;orig)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_imposta { get; set; }

    /// <summary>
    /// tipo reg. iva orig.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_tregiva { get; set; } = null!;

    /// <summary>
    /// num reg. iva orig.
    /// </summary>
    public short ti_nregiva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ti_darave { get; set; } = null!;
}
