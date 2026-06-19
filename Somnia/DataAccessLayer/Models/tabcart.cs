using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella  requisiti artigiani
/// </summary>
[Table("tabcart")]
public partial class tabcart
{
    /// <summary>
    /// Codice requisiti artigiani
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcart { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descart { get; set; } = null!;
}
