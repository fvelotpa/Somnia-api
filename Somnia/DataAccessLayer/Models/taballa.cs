using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Fasce di redd.allev.animali
/// </summary>
[PrimaryKey("tb_codalla", "tb_anno")]
[Table("taballa")]
public partial class taballa
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codalla { get; set; }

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
    public string? tb_desalla { get; set; }

    /// <summary>
    /// Valore dell&apos;elemento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valore { get; set; }
}
