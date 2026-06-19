using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codcaua", "codditt")]
[Table("tabcaua")]
public partial class tabcaua
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Causale Annullamento
    /// </summary>
    [Key]
    public short tb_codcaua { get; set; }

    /// <summary>
    /// Descrizione Causale
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_descaua { get; set; }
}
