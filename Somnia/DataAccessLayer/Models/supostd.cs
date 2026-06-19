using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (righe, dettaglio) (SU)
/// </summary>
[PrimaryKey("spd_postid", "spd_riga")]
[Table("supostd")]
[Index("codditt", Name = "supostd_codditt")]
[Index("spd_postid", Name = "supostd_sur_relid")]
public partial class supostd
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spd_postid { get; set; }

    /// <summary>
    /// riga del dettaglio, progressivo nel id post
    /// </summary>
    [Key]
    public int spd_riga { get; set; }

    /// <summary>
    /// tipo:&apos;D&apos;=Doc,&apos;O&apos;=Ord,&apos;G&apos;=Off,&apos;A&apos;=Art,&apos;C&apos;=Conto,&apos;L&apos;=Lead,&apos;F&apos;=File,&apos;W&apos;=Web,&apos;P&apos;=P.Nota,&apos;T&apos;=Contr,&apos;H&apos;=Chiam,&apos;R&apos;=Dataw
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spd_tipo { get; set; } = null!;

    /// <summary>
    /// percorso di rete del file relativo\Pagina Web
    /// </summary>
    [Unicode(false)]
    public string? spd_path { get; set; }

    /// <summary>
    /// ID univoco del file
    /// </summary>
    [StringLength(255)]
    public string? spd_idfile { get; set; }

    /// <summary>
    /// Ditta entità gestionale
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string spd_codart { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int spd_conto { get; set; }

    /// <summary>
    /// Tipo documento\Ordine\Offerta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spd_tipork { get; set; } = null!;

    /// <summary>
    /// Anno documento\Ordine\Offerta
    /// </summary>
    public short spd_anno { get; set; }

    /// <summary>
    /// Serie documento\Ordine\Offerta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string spd_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento\Ordine\Offerta
    /// </summary>
    public int spd_numdoc { get; set; }

    /// <summary>
    /// n. versione Offerta
    /// </summary>
    public int spd_vers { get; set; }

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    public int spd_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    public int spd_rigareg { get; set; }

    /// <summary>
    /// Numero contratto customer service
    /// </summary>
    public int spd_numcontr { get; set; }

    /// <summary>
    /// Cod. chiamata customer service
    /// </summary>
    public int spd_codchia { get; set; }

    /// <summary>
    /// Codice tipo analisi (datawarehouse impostazioni)
    /// </summary>
    public short spd_coddwim { get; set; }

    /// <summary>
    /// Stringa 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spd_str1 { get; set; }

    /// <summary>
    /// Stringa 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spd_str2 { get; set; }

    /// <summary>
    /// Stringa 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spd_str3 { get; set; }

    /// <summary>
    /// Stringa 4
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spd_str4 { get; set; }

    /// <summary>
    /// Stringa 5
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? spd_str5 { get; set; }

    /// <summary>
    /// Intero 1
    /// </summary>
    public int spd_int1 { get; set; }

    /// <summary>
    /// Intero 2
    /// </summary>
    public int spd_int2 { get; set; }

    /// <summary>
    /// Intero 3
    /// </summary>
    public int spd_int3 { get; set; }

    /// <summary>
    /// Intero 4
    /// </summary>
    public int spd_int4 { get; set; }

    /// <summary>
    /// Intero 5
    /// </summary>
    public int spd_int5 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_dat1 { get; set; }

    /// <summary>
    /// Data 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_dat2 { get; set; }

    /// <summary>
    /// Data 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_dat3 { get; set; }

    /// <summary>
    /// Data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_dat4 { get; set; }

    /// <summary>
    /// Data 5
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spd_dat5 { get; set; }
}
