using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi registri Iva
/// </summary>
[PrimaryKey("codditt", "tb_tiporeg", "tb_numereg", "tb_anno", "tb_pcodiva")]
[Table("tabpriv")]
public partial class tabpriv
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo registro
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiporeg { get; set; } = null!;

    /// <summary>
    /// Numero registro
    /// </summary>
    [Key]
    public short tb_numereg { get; set; }

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Codice iva
    /// </summary>
    [Key]
    public short tb_pcodiva { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imponib { get; set; }

    /// <summary>
    /// Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imposta { get; set; }
}
