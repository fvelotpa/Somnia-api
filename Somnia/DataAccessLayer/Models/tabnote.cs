using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Note generali e note cli/forn
/// </summary>
[PrimaryKey("tb_codnote", "codditt")]
[Table("tabnote")]
public partial class tabnote
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo della nota
    /// </summary>
    [Key]
    public int tb_codnote { get; set; }

    /// <summary>
    /// Descr. breve uso della nota
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string tb_desnote { get; set; } = null!;

    /// <summary>
    /// Tipo nota  G=generale, S=speciale(cli/forn)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiponot { get; set; } = null!;

    /// <summary>
    /// Cod. conto (cli/forn) (0 se generale)
    /// </summary>
    public int tb_contonot { get; set; }

    /// <summary>
    /// testo della nota
    /// </summary>
    [Unicode(false)]
    public string? tb_testonot { get; set; }

    /// <summary>
    /// Ins. in ordini (solo per gli speciali)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_insord { get; set; } = null!;

    /// <summary>
    /// Ins. in ddt (solo per gli speciali)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_insddt { get; set; } = null!;

    /// <summary>
    /// Ins. in fattura (solo per gli speciali)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_insfat { get; set; } = null!;

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short tb_tipobf { get; set; }
}
