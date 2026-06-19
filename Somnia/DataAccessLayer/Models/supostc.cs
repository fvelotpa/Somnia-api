using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (classificazione, tipo post) (SU)
/// </summary>
[PrimaryKey("spd_postid", "spd_codsutp")]
[Table("supostc")]
[Index("spd_postid", Name = "supostc_sur_relid")]
public partial class supostc
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spd_postid { get; set; }

    /// <summary>
    /// tipo post
    /// </summary>
    [Key]
    public short spd_codsutp { get; set; }
}
