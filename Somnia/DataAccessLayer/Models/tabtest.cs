using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Test di controllo
/// </summary>
[PrimaryKey("tb_codtest", "tb_anno")]
[Table("tabtest")]
public partial class tabtest
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codtest { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destest { get; set; }

    /// <summary>
    /// Primo importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_priimp { get; set; }

    /// <summary>
    /// Secondo importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_secimp { get; set; }

    /// <summary>
    /// Terzo importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_terimp { get; set; }
}
