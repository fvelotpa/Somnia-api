using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Regimi statistici (CEE)
/// </summary>
public partial class tabrstum
{
    /// <summary>
    /// Cod. regime statistico
    /// </summary>
    [Key]
    public short tb_codrsta { get; set; }

    /// <summary>
    /// Descr regime statistico
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desrsta { get; set; }

    /// <summary>
    /// Cod. incoterms
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_cincoterms { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ccond { get; set; } = null!;
}
