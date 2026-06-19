using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scala taglie (TCO)
/// </summary>
[PrimaryKey("tb_codtagl", "codditt")]
[Table("tabtagl")]
public partial class tabtagl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice scala taglie
    /// </summary>
    [Key]
    public short tb_codtagl { get; set; }

    /// <summary>
    /// Descrizione Scala taglie
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destagl { get; set; }

    /// <summary>
    /// Dest. 1.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest01 { get; set; } = null!;

    /// <summary>
    /// Dest. 2.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest02 { get; set; } = null!;

    /// <summary>
    /// Dest. 3.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest03 { get; set; } = null!;

    /// <summary>
    /// Dest. 4.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest04 { get; set; } = null!;

    /// <summary>
    /// Dest. 5.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest05 { get; set; } = null!;

    /// <summary>
    /// Dest. 6.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest06 { get; set; } = null!;

    /// <summary>
    /// Dest. 7.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest07 { get; set; } = null!;

    /// <summary>
    /// Dest. 8.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest08 { get; set; } = null!;

    /// <summary>
    /// Dest. 9.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest09 { get; set; } = null!;

    /// <summary>
    /// Dest. 10.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest10 { get; set; } = null!;

    /// <summary>
    /// Dest. 11.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest11 { get; set; } = null!;

    /// <summary>
    /// Dest. 12.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest12 { get; set; } = null!;

    /// <summary>
    /// Dest. 13.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest13 { get; set; } = null!;

    /// <summary>
    /// Dest. 14.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest14 { get; set; } = null!;

    /// <summary>
    /// Dest. 15.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest15 { get; set; } = null!;

    /// <summary>
    /// Dest. 16.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest16 { get; set; } = null!;

    /// <summary>
    /// Dest. 17.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest17 { get; set; } = null!;

    /// <summary>
    /// Dest. 18.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest18 { get; set; } = null!;

    /// <summary>
    /// Dest. 19.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest19 { get; set; } = null!;

    /// <summary>
    /// Dest. 20.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest20 { get; set; } = null!;

    /// <summary>
    /// Dest. 21.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest21 { get; set; } = null!;

    /// <summary>
    /// Dest. 22.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest22 { get; set; } = null!;

    /// <summary>
    /// Dest. 23.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest23 { get; set; } = null!;

    /// <summary>
    /// Dest. 24.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_dest24 { get; set; } = null!;
}
