using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "iyt_numtras", "iyt_codmaster")]
public partial class icomreptra
{
    /// <summary>
    /// cod. ditta (slave)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero trascodifica
    /// </summary>
    [Key]
    public short iyt_numtras { get; set; }

    /// <summary>
    /// Cod. Master
    /// </summary>
    [Key]
    public int iyt_codmaster { get; set; }

    /// <summary>
    /// Cod. Slave
    /// </summary>
    public int iyt_codslave { get; set; }
}
