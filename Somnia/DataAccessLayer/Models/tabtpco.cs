using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella contabilizzazione ritenute
/// </summary>
[Table("tabtpco")]
public partial class tabtpco
{
    /// <summary>
    /// Cod. tipo compenso
    /// </summary>
    [Key]
    public short tb_codtpco { get; set; }

    /// <summary>
    /// Descr. tipo compenso
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_destpco { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perrite { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percomp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prpercomp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prperritedit { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prperriteper { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtrib { get; set; } = null!;

    /// <summary>
    /// causale ric. fattura/ricevuta
    /// </summary>
    public short tb_cauric { get; set; }

    /// <summary>
    /// causale pagamento
    /// </summary>
    public short tb_caupag { get; set; }

    /// <summary>
    /// conto compenso
    /// </summary>
    public int tb_concomp { get; set; }

    /// <summary>
    /// conto non soggetti
    /// </summary>
    public int tb_connons { get; set; }

    /// <summary>
    /// conto ente previdenziale
    /// </summary>
    public int tb_conenpr { get; set; }

    /// <summary>
    /// conto costo contributi pev.
    /// </summary>
    public int tb_concosp { get; set; }

    /// <summary>
    /// cod. pag. versamento rit .fiscale
    /// </summary>
    public short tb_codpagfisc { get; set; }

    /// <summary>
    /// cod. pag. versamento rit. prev.
    /// </summary>
    public short tb_codpagpr { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tb_cau770 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_770d1 { get; set; } = null!;

    /// <summary>
    /// cod. iva compenso
    /// </summary>
    public short tb_codivac { get; set; }

    /// <summary>
    /// cod. iva altri importi
    /// </summary>
    public short tb_codivaai { get; set; }

    /// <summary>
    /// conto erario ritenute
    /// </summary>
    public int tb_conerar { get; set; }

    /// <summary>
    /// conto altri prev.
    /// </summary>
    public int tb_conaprev { get; set; }

    /// <summary>
    /// conto contrib fondo prof.
    /// </summary>
    public int tb_concofp { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_maxinps { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_maxscagl { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prpercom2 { get; set; }

    /// <summary>
    /// controp compenso
    /// </summary>
    public short tb_contrcomp { get; set; }

    /// <summary>
    /// controp non soggetti
    /// </summary>
    public short tb_contrnons { get; set; }

    /// <summary>
    /// controp ente previdenziale
    /// </summary>
    public short tb_contrenpr { get; set; }

    /// <summary>
    /// controp costo contributi pev.
    /// </summary>
    public short tb_contrcosp { get; set; }

    /// <summary>
    /// controp erario ritenute
    /// </summary>
    public short tb_contrerar { get; set; }

    /// <summary>
    /// controp altri prev.
    /// </summary>
    public short tb_contraprev { get; set; }

    /// <summary>
    /// controp contrib fondo prof.
    /// </summary>
    public short tb_contrcofp { get; set; }
}
