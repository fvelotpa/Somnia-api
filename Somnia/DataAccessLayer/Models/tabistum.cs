using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici Attività Istat (obsoleta)
/// </summary>
public partial class tabistum
{
    /// <summary>
    /// Cod. Attività ISTAT
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codista { get; set; } = null!;

    /// <summary>
    /// Descr. attività ISTAT
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tb_desista { get; set; }

    /// <summary>
    /// Tipologia questionario per SS
    /// </summary>
    public short tb_tipoques { get; set; }

    /// <summary>
    /// Cod. questionario
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codques { get; set; }

    /// <summary>
    /// cod. studio di settore
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_codstse { get; set; }

    /// <summary>
    /// anno attivazione studio di settore
    /// </summary>
    public short tb_annoatss { get; set; }
}
