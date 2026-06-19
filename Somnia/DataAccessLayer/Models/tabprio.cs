using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codprio")]
[Table("tabprio")]
public partial class tabprio
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice priorità cliente
    /// </summary>
    [Key]
    [StringLength(9)]
    [Unicode(false)]
    public string tb_codprio { get; set; } = null!;

    /// <summary>
    /// Descrizione priorità cliente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desprio { get; set; } = null!;
}
