using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione POS
/// </summary>
[PrimaryKey("codditt", "tb_codcpos")]
public partial class tabcpo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice POS
    /// </summary>
    [Key]
    public int tb_codcpos { get; set; }

    /// <summary>
    /// Descrizione POS
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descpos { get; set; }

    /// <summary>
    /// Percorso file IN
    /// </summary>
    [StringLength(255)]
    public string? tb_filein { get; set; }

    /// <summary>
    /// Percorso file OUT
    /// </summary>
    [StringLength(255)]
    public string? tb_fileout { get; set; }

    /// <summary>
    /// Timeout di Business
    /// </summary>
    public int tb_timeout { get; set; }

    /// <summary>
    /// Tipologia di POS (defualt DoremiPos)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipopos { get; set; } = null!;

    /// <summary>
    /// Sul pos è possibile utilizzare solo la stessa tipologia pagamento scelta in business
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_bloccapaga { get; set; } = null!;

    /// <summary>
    /// Percorso di configurazione
    /// </summary>
    [StringLength(255)]
    public string? tb_fileconfig { get; set; }

    /// <summary>
    /// Tipologia di POS (defualt DoremiPos)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoconn { get; set; } = null!;

    /// <summary>
    /// IP collegamento ethernet
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_ipeth { get; set; }

    /// <summary>
    /// Porta collegamento ethernet
    /// </summary>
    public int tb_portaeth { get; set; }

    /// <summary>
    /// Porta com
    /// </summary>
    public short tb_portacom { get; set; }

    /// <summary>
    /// Baoud com
    /// </summary>
    public int tb_baudcom { get; set; }

    /// <summary>
    /// Stop Com
    /// </summary>
    public short tb_stopcom { get; set; }

    /// <summary>
    /// Bit Com
    /// </summary>
    public short tb_bitcom { get; set; }

    /// <summary>
    /// Parity Com
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tb_paritycom { get; set; }

    /// <summary>
    /// Password
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_password { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 1
    /// </summary>
    public int tb_cfgnum1 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 2
    /// </summary>
    public int tb_cfgnum2 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 3
    /// </summary>
    public int tb_cfgnum3 { get; set; }

    /// <summary>
    /// Per eventuali configurazione Numerico 4
    /// </summary>
    public int tb_cfgnum4 { get; set; }

    /// <summary>
    /// Check generico 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk1 { get; set; } = null!;

    /// <summary>
    /// Check generico 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk2 { get; set; } = null!;

    /// <summary>
    /// Check generico 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk3 { get; set; } = null!;

    /// <summary>
    /// Check generico 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cfgchk4 { get; set; } = null!;

    /// <summary>
    /// Stringa generica 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr1 { get; set; }

    /// <summary>
    /// Stringa generica 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr2 { get; set; }

    /// <summary>
    /// Stringa generica 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr3 { get; set; }

    /// <summary>
    /// Stringa generica 4
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_cfgstr4 { get; set; }
}
