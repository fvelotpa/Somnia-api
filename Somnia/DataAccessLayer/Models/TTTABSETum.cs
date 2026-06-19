using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codseta", "codditt")]
[Table("TTTABSETA")]
public partial class TTTABSETum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice settore
    /// </summary>
    [Key]
    public int tb_codseta { get; set; }

    /// <summary>
    /// Descrizione settore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desseta { get; set; }

    /// <summary>
    /// Codice area a cui il settore app.
    /// </summary>
    public short tb_areaseta { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desarea { get; set; }

    public short tb_idseta { get; set; }
}
