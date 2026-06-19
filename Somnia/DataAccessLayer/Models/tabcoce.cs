using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizz. contabilità generale
/// </summary>
[Table("tabcoce")]
public partial class tabcoce
{
    /// <summary>
    /// Cod. contab. cespiti
    /// </summary>
    [Key]
    public short tb_codcoce { get; set; }

    /// <summary>
    /// Descr. contab. cespiti
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_descoce { get; set; } = null!;

    /// <summary>
    /// Tipo ammortamento (I=indiretto, tramite fondo amm., D=diretto, in conto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipamm { get; set; } = null!;

    public short tb_caucamord { get; set; }

    public short tb_caucamsem { get; set; }

    public short tb_caucamorp { get; set; }

    public short tb_caucamsep { get; set; }

    public short tb_caucplus { get; set; }

    public short tb_caucminus { get; set; }

    /// <summary>
    /// Contro ammortamento normale
    /// </summary>
    public short tb_contramno { get; set; }

    /// <summary>
    /// Contro ammortemnto anticipato
    /// </summary>
    public short tb_contraman { get; set; }

    /// <summary>
    /// Contro amm. accellerato
    /// </summary>
    public short tb_contramac { get; set; }

    /// <summary>
    /// Contro amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    public short tb_contramim { get; set; }

    public short tb_contrampe { get; set; }

    /// <summary>
    /// Contro amm. a mannaia
    /// </summary>
    public short tb_contramma { get; set; }

    /// <summary>
    /// Contro amm. cespiti val inf. al milione, spesabili
    /// </summary>
    public short tb_contramspe { get; set; }

    /// <summary>
    /// Contro amm. n.d. normale
    /// </summary>
    public short tb_contrndno { get; set; }

    /// <summary>
    /// Contro amm. n.d. anticipato
    /// </summary>
    public short tb_contrndan { get; set; }

    /// <summary>
    /// Contro amm. n.d. accellerato
    /// </summary>
    public short tb_contrndac { get; set; }

    /// <summary>
    /// Contro fondo ammortamento normale (idem sotto)
    /// </summary>
    public short tb_contrfamno { get; set; }

    /// <summary>
    /// Contro ammortemnto anticipato
    /// </summary>
    public short tb_contrfaman { get; set; }

    /// <summary>
    /// Contro amm. accellerato
    /// </summary>
    public short tb_contrfamac { get; set; }

    /// <summary>
    /// Contro amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    public short tb_contrfamim { get; set; }

    public short tb_contrfampe { get; set; }

    /// <summary>
    /// Contro amm. a mannaia
    /// </summary>
    public short tb_contrfamma { get; set; }

    /// <summary>
    /// Contro amm. cespiti val inf. al milione, spesabili
    /// </summary>
    public short tb_contrfamspe { get; set; }

    /// <summary>
    /// Contro amm. n.d. normale
    /// </summary>
    public short tb_contrfndno { get; set; }

    /// <summary>
    /// Contro amm. n.d. anticipato
    /// </summary>
    public short tb_contrfndan { get; set; }

    /// <summary>
    /// Contro amm. n.d. accellerato
    /// </summary>
    public short tb_contrfndac { get; set; }

    /// <summary>
    /// Contro plusvalenza
    /// </summary>
    public short tb_contrplus { get; set; }

    /// <summary>
    /// Contro minusvalenza
    /// </summary>
    public short tb_contrminus { get; set; }

    /// <summary>
    /// Contro plusvalenza non tassabile
    /// </summary>
    public short tb_contrplusnt { get; set; }

    /// <summary>
    /// Contro minusvalenza non deduc.
    /// </summary>
    public short tb_contrminund { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstfo { get; set; }

    /// <summary>
    /// N. reg. iva acq. semplificate ammortamenti
    /// </summary>
    public short tb_nregiac { get; set; }

    /// <summary>
    /// N. reg. iva vend/corr  semplificate plusvalenze
    /// </summary>
    public short tb_nregive { get; set; }

    /// <summary>
    /// N. reg. iva acq. semplificate minusvalenze
    /// </summary>
    public short tb_nregico { get; set; }

    /// <summary>
    /// descr. p.nota ammortamento normale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desamno { get; set; }

    /// <summary>
    /// descr. p.nota ammortemnto anticipato ecc.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desaman { get; set; }

    /// <summary>
    /// Contro amm. accellerato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desamac { get; set; }

    /// <summary>
    /// Contro amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desamim { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desampe { get; set; }

    /// <summary>
    /// Contro amm. a mannaia
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desamma { get; set; }

    /// <summary>
    /// Contro amm. cespiti val inf. al milione, spesabili
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desamspe { get; set; }

    /// <summary>
    /// Contro amm. n.d. normale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desndno { get; set; }

    /// <summary>
    /// Contro amm. n.d. anticipato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desndan { get; set; }

    /// <summary>
    /// Contro amm. n.d. accellerato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desndac { get; set; }

    /// <summary>
    /// Contro ammortamento normale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfamno { get; set; }

    /// <summary>
    /// Contro ammortemnto anticipato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfaman { get; set; }

    /// <summary>
    /// Contro amm. accellerato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfamac { get; set; }

    /// <summary>
    /// Contro amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfamim { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfampe { get; set; }

    /// <summary>
    /// Contro amm. a mannaia
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfamma { get; set; }

    /// <summary>
    /// Contro amm. cespiti val inf. al milione, spesabili
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfamspe { get; set; }

    /// <summary>
    /// Contro amm. n.d. normale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfndno { get; set; }

    /// <summary>
    /// Contro amm. n.d. anticipato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfndan { get; set; }

    /// <summary>
    /// Contro amm. n.d. accellerato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desfndac { get; set; }

    /// <summary>
    /// Contro plusvalenza
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desplus { get; set; }

    /// <summary>
    /// Contro minusvalenza
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desminus { get; set; }

    /// <summary>
    /// Contro plusvalenza non tassabile
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desplusnt { get; set; }

    /// <summary>
    /// Contro minusvalenza non deduc.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desminund { get; set; }

    /// <summary>
    /// tipo reg. iva plusvalenze(V=vendite C=corrispettivi N= automatico) &apos; fin qui 10.0
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tregivapl { get; set; } = null!;

    /// <summary>
    /// Conto ammortamento normale
    /// </summary>
    public int tb_conamno { get; set; }

    /// <summary>
    /// Conto ammortemnto anticipato
    /// </summary>
    public int tb_conaman { get; set; }

    /// <summary>
    /// Conto amm. accellerato
    /// </summary>
    public int tb_conamac { get; set; }

    /// <summary>
    /// Conto amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    public int tb_conamim { get; set; }

    /// <summary>
    /// Conto amm. a mannaia
    /// </summary>
    public int tb_conamma { get; set; }

    /// <summary>
    /// Conto amm. cespiti val inf. al milione, spesabili
    /// </summary>
    public int tb_conamspe { get; set; }

    /// <summary>
    /// Conto amm. n.d. normale
    /// </summary>
    public int tb_conndno { get; set; }

    /// <summary>
    /// Conto amm. n.d. anticipato
    /// </summary>
    public int tb_conndan { get; set; }

    /// <summary>
    /// Conto amm. n.d. accellerato
    /// </summary>
    public int tb_conndac { get; set; }

    /// <summary>
    /// Conto fondo ammortamento normale (idem sotto)
    /// </summary>
    public int tb_confamno { get; set; }

    /// <summary>
    /// Conto ammortemnto anticipato
    /// </summary>
    public int tb_confaman { get; set; }

    /// <summary>
    /// Conto amm. accellerato
    /// </summary>
    public int tb_confamac { get; set; }

    /// <summary>
    /// Conto amm inf. al minimo (&lt;50% del normale)
    /// </summary>
    public int tb_confamim { get; set; }

    /// <summary>
    /// Conto amm. a mannaia
    /// </summary>
    public int tb_confamma { get; set; }

    /// <summary>
    /// Conto amm. cespiti val inf. al milione, spesabili
    /// </summary>
    public int tb_confamspe { get; set; }

    /// <summary>
    /// Conto amm. n.d. normale
    /// </summary>
    public int tb_confndno { get; set; }

    /// <summary>
    /// Conto amm. n.d. anticipato
    /// </summary>
    public int tb_confndan { get; set; }

    /// <summary>
    /// Conto amm. n.d. accellerato
    /// </summary>
    public int tb_confndac { get; set; }

    /// <summary>
    /// Conto plusvalenza
    /// </summary>
    public int tb_conplus { get; set; }

    /// <summary>
    /// Conto minusvalenza
    /// </summary>
    public int tb_conminus { get; set; }

    /// <summary>
    /// Conto plusvalenza non tassabile
    /// </summary>
    public int tb_conplusnt { get; set; }

    /// <summary>
    /// Conto minusvalenza non deduc.
    /// </summary>
    public int tb_conminund { get; set; }
}
