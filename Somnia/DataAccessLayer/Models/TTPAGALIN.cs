using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tl_codpaga", "tl_codling")]
[Table("TTPAGALIN")]
public partial class TTPAGALIN
{
    [Key]
    public int instid { get; set; }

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

    [StringLength(30)]
    [Unicode(false)]
    public string? tl_desling { get; set; }
}
