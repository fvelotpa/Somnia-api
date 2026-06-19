using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Natura transazione (CEE)
/// </summary>
[Table("tabntra")]
public partial class tabntra
{
    /// <summary>
    /// Cod. natura transazione
    /// </summary>
    [Key]
    public short tb_codntra { get; set; }

    /// <summary>
    /// descr. natura transazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desntra { get; set; }
}
