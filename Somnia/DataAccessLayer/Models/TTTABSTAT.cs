using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codstat")]
[Table("TTTABSTAT")]
public partial class TTTABSTAT
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Sigla stato
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codstat { get; set; } = null!;

    /// <summary>
    /// Nome Stato
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desstat { get; set; }

    /// <summary>
    /// Sigla Iso/UE
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_siglacee { get; set; }

    /// <summary>
    /// Cod. stato estero per 770
    /// </summary>
    public short tb_cod770 { get; set; }

    /// <summary>
    /// Cod. valuta dello stato
    /// </summary>
    public short tb_codvstat { get; set; }

    /// <summary>
    /// des. valuta dello stato (unbound)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tb_desvalus { get; set; }

    /// <summary>
    /// Stato della UE (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ue { get; set; } = null!;

    /// <summary>
    /// Sigla Iso  per tutti gli stati
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_siglaiso { get; set; }

    /// <summary>
    /// Cod. alfan. per controllo cod. fiscale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codpercf { get; set; }

    /// <summary>
    /// cod. nazionalità
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_codnaz { get; set; }
}
