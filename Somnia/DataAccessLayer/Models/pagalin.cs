using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Descriz. pagamenti in lingua
/// </summary>
[PrimaryKey("tl_codpaga", "tl_codling")]
[Table("pagalin")]
public partial class pagalin
{
    /// <summary>
    /// Cod. pagamento
    /// </summary>
    [Key]
    public short tl_codpaga { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione pagamento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_despaga { get; set; }
}
