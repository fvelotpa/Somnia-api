using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzassdisp")]
[Index("codditt", "tta_dsanno", "tta_dsnumord", "tta_dsriga", "tta_dsserie", "tta_dstipork", Name = "zzassdisp_dispmovord")]
[Index("codditt", "tta_dsprogrol", Name = "zzassdisp_dispordlist")]
[Index("codditt", "tta_faanno", "tta_fanumord", "tta_fariga", "tta_faserie", "tta_fatipork", Name = "zzassdisp_fattmovord")]
[Index("codditt", "tta_faprogrol", Name = "zzassdisp_fattordlist")]
[Index("tta_codart", "tta_fase", "tta_codmaga", "tta_commeca", Name = "zzassdisp_key2")]
public partial class zzassdisp
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Instid (NB: usato per la commessa del task solo sui rk con fa_taskid &lt;&gt; 0 Rel 12 estensioni PM)
    /// </summary>
    public int instid { get; set; }

    /// <summary>
    /// Contatore
    /// </summary>
    [Key]
    public int tta_progr { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tta_codart { get; set; } = null!;

    /// <summary>
    /// Magazzino
    /// </summary>
    public short tta_codmaga { get; set; }

    /// <summary>
    /// Commessa su ordini/impegni/magazzino
    /// </summary>
    public int tta_commeca { get; set; }

    /// <summary>
    /// Fase (per i soli articoli gestiti a fase)
    /// </summary>
    public short tta_fase { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tta_quant { get; set; }

    /// <summary>
    /// Tipo ordine (riferimento fabbisogno)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_fatipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine (riferimento fabbisogno)
    /// </summary>
    public short tta_faanno { get; set; }

    /// <summary>
    /// Serie ordine (riferimento fabbisogno)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tta_faserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine (riferimento fabbisogno)
    /// </summary>
    public int tta_fanumord { get; set; }

    /// <summary>
    /// Riga ordine (riferimento fabbisogno)
    /// </summary>
    public int tta_fariga { get; set; }

    /// <summary>
    /// Lista di produzione (riferimento fabbisogno)
    /// </summary>
    public int tta_faprogrlp { get; set; }

    /// <summary>
    /// Prev. di vendita (riferimento fabbisogno)
    /// </summary>
    public int tta_faprogrpv { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine (riferimento fabbisogno)
    /// </summary>
    public int tta_faprogrol { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine TEMPORANEA (riferimento fabbisogno)
    /// </summary>
    public int tta_fatprogrol { get; set; }

    /// <summary>
    /// Data consegna (riferimento fabbisogno)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tta_fadatcons { get; set; }

    /// <summary>
    /// Tipo ordine (riferimento disponibilità)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_dstipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine (riferimento disponibilità)
    /// </summary>
    public short tta_dsanno { get; set; }

    /// <summary>
    /// Serie ordine (riferimento disponibilità)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tta_dsserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine (riferimento disponibilità)
    /// </summary>
    public int tta_dsnumord { get; set; }

    /// <summary>
    /// Riga ordine (riferimento disponibilità)
    /// </summary>
    public int tta_dsriga { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine (riferimento disponibilità)
    /// </summary>
    public int tta_dsprogrol { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine TEMPORANEA (riferimento disponibilità)
    /// </summary>
    public int tta_dstprogrol { get; set; }

    /// <summary>
    /// Data consegna (riferimento disponibilità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tta_dsdatcons { get; set; }

    /// <summary>
    /// TaskId  (riferimento fabbisogno)
    /// </summary>
    public int tta_fataskid { get; set; }

    /// <summary>
    /// Giacenza corrente (riferimento disponibilità)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_dsgiac { get; set; } = null!;

    /// <summary>
    /// non gestito per ora
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_fissa { get; set; } = null!;

    /// <summary>
    /// Commessa su ordini/impegni
    /// </summary>
    public int tta_commecaord { get; set; }

    /// <summary>
    /// 0=disponibilità libera, 1=disponibilità utilizzata
    /// </summary>
    public short tta_libera { get; set; }

    /// <summary>
    /// fabb. implicito (se S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_faimpl { get; set; } = null!;

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tta_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short tta_tcindtagl { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tta_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tta_opnome { get; set; } = null!;

    /// <summary>
    /// articolo del fabbisogno
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tta_facodart { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tta_noann { get; set; } = null!;

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short tta_codstab { get; set; }
}
