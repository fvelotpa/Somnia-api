using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Status Commerciale
/// </summary>
[Table("tabstco")]
public partial class tabstco
{
    /// <summary>
    /// Identificativo status commerciale
    /// </summary>
    [Key]
    public short tb_codstco { get; set; }

    /// <summary>
    /// Descr. Status Commerciale
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_desstco { get; set; } = null!;

    /// <summary>
    /// Record utilizzabile da: L=Lead, C=Contatti, E=Entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_usatoper { get; set; } = null!;
}
