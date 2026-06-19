using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codmaca", "codditt")]
[Table("TTTABMACA")]
public partial class TTTABMACA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Mastro CA
    /// </summary>
    [Key]
    public int tb_codmaca { get; set; }

    /// <summary>
    /// Descrizione Mastro CA
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmaca { get; set; }

    /// <summary>
    /// Classe di Contabilita&apos; CA
    /// </summary>
    public short tb_clasmaca { get; set; }

    /// <summary>
    /// Segno normale (dare/avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;

    /// <summary>
    /// Descr. classe di CA
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclca { get; set; }

    /// <summary>
    /// id. del mastro di ca
    /// </summary>
    public short tb_idmastro { get; set; }
}
