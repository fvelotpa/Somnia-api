using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi di ventiilazione (acquisti)
/// </summary>
[PrimaryKey("codditt", "tb_tipoma", "tb_ntmacq", "tb_anno", "tb_mcodiva")]
[Table("tabprve")]
public partial class tabprve
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Sempre Blank
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoma { get; set; } = null!;

    /// <summary>
    /// Cod. attività (di tabatti)
    /// </summary>
    [Key]
    public short tb_ntmacq { get; set; }

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Codice iva acquisto
    /// </summary>
    [Key]
    public short tb_mcodiva { get; set; }

    /// <summary>
    /// Imponibile acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mimponib { get; set; }

    /// <summary>
    /// Imposta acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mimposta { get; set; }

    /// <summary>
    /// Cod. iva per corrispettivi relativo (se diverso) (obsoleto)
    /// </summary>
    public short tb_mvcodiva { get; set; }
}
