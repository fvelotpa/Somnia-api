using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcauc")]
[Table("TTTABCAUC")]
public partial class TTTABCAUC
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short tb_codcauc { get; set; }

    /// <summary>
    /// Descrizione Causale
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_descauc { get; set; }

    /// <summary>
    /// Tipo registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipreg { get; set; } = null!;

    /// <summary>
    /// Tipo operazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipmov { get; set; } = null!;

    /// <summary>
    /// Conto Iva da Movimentare
    /// </summary>
    public int tb_contiva { get; set; }

    /// <summary>
    /// Obbligatorio la data docum.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbddoc { get; set; } = null!;

    /// <summary>
    /// Obbligatorio il num. doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbndoc { get; set; } = null!;

    /// <summary>
    /// Obbligatorio il num. protocollo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbnpro { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (1)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_1 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_2 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_3 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (4)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_4 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (5)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_5 { get; set; } = null!;

    /// <summary>
    /// Conto dare (1)
    /// </summary>
    public int tb_cd_1 { get; set; }

    /// <summary>
    /// Conto dare (2)
    /// </summary>
    public int tb_cd_2 { get; set; }

    /// <summary>
    /// Conto dare (3)
    /// </summary>
    public int tb_cd_3 { get; set; }

    /// <summary>
    /// Conto dare (4)
    /// </summary>
    public int tb_cd_4 { get; set; }

    /// <summary>
    /// Conto dare (5)
    /// </summary>
    public int tb_cd_5 { get; set; }

    /// <summary>
    /// Tipo Conto avere (1)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_1 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_2 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_3 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (4)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_4 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (5)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_5 { get; set; } = null!;

    /// <summary>
    /// Conto avere (1)
    /// </summary>
    public int tb_ca_1 { get; set; }

    /// <summary>
    /// Conto avere (2)
    /// </summary>
    public int tb_ca_2 { get; set; }

    /// <summary>
    /// Conto avere (3)
    /// </summary>
    public int tb_ca_3 { get; set; }

    /// <summary>
    /// Conto avere (4)
    /// </summary>
    public int tb_ca_4 { get; set; }

    /// <summary>
    /// Conto avere (5)
    /// </summary>
    public int tb_ca_5 { get; set; }

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short tb_numregi { get; set; }

    /// <summary>
    /// Totalizz. Monte Acquisti
    /// </summary>
    public short tb_totmacq { get; set; }

    /// <summary>
    /// Segno Conto Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_segnoiva { get; set; } = null!;

    /// <summary>
    /// 2.o Conto Iva da movimentare
    /// </summary>
    public int tb_contiva2 { get; set; }

    /// <summary>
    /// Segno 2.o Conto Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_segnoiva2 { get; set; } = null!;

    /// <summary>
    /// Tipo 2.o registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipreg2 { get; set; } = null!;

    /// <summary>
    /// Numero 2.o registro Iva
    /// </summary>
    public short tb_numregi2 { get; set; }

    /// <summary>
    /// Entra nei cespiti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcesp { get; set; } = null!;

    /// <summary>
    /// Entra nelle ritenute
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flriten { get; set; } = null!;

    /// <summary>
    /// Entra nei dati Intra
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flintra { get; set; } = null!;

    /// <summary>
    /// Causale mov. cespiti (non usato)
    /// </summary>
    public short tb_caumovc { get; set; }

    /// <summary>
    /// Tipo conto dare (6)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_6 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (7)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_7 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (8)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_8 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (9)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_9 { get; set; } = null!;

    /// <summary>
    /// Tipo conto dare (10)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_10 { get; set; } = null!;

    /// <summary>
    /// Conto dare (1)
    /// </summary>
    public int tb_cd_6 { get; set; }

    /// <summary>
    /// Conto dare (2)
    /// </summary>
    public int tb_cd_7 { get; set; }

    /// <summary>
    /// Conto dare (3)
    /// </summary>
    public int tb_cd_8 { get; set; }

    /// <summary>
    /// Conto dare (4)
    /// </summary>
    public int tb_cd_9 { get; set; }

    /// <summary>
    /// Conto dare (5)
    /// </summary>
    public int tb_cd_10 { get; set; }

    /// <summary>
    /// Tipo Conto avere (1)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_6 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_7 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (3)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_8 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (4)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_9 { get; set; } = null!;

    /// <summary>
    /// Tipo Conto avere (5)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_10 { get; set; } = null!;

    /// <summary>
    /// Conto avere (1)
    /// </summary>
    public int tb_ca_6 { get; set; }

    /// <summary>
    /// Conto avere (2)
    /// </summary>
    public int tb_ca_7 { get; set; }

    /// <summary>
    /// Conto avere (3)
    /// </summary>
    public int tb_ca_8 { get; set; }

    /// <summary>
    /// Conto avere (4)
    /// </summary>
    public int tb_ca_9 { get; set; }

    /// <summary>
    /// Conto avere (5)
    /// </summary>
    public int tb_ca_10 { get; set; }

    /// <summary>
    /// Gestione data comp. iva (Blank=solo liq., R=liq+reg. ,P=solo plaf, Q=liq+plaf, T=liq+reg+plaf)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestdtciva { get; set; } = null!;

    /// <summary>
    /// Descr. conto iva
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descontiva { get; set; }

    /// <summary>
    /// Descr. conto iva 2
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descontiva2 { get; set; }

    /// <summary>
    /// Descr.caus. mov. cespiti
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descamc { get; set; }
}
